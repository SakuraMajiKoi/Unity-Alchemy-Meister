"""Start owned players on their own Windows desktop, and watch that they never own the user's foreground. Used by Run-SaveMilestone.py.

A hidden player window can still be activated by Windows, and would then receive the user's typing (measured in run CodexLoad946Slot106D). A window on
another desktop of the same session cannot become the foreground window of the user's desktop.

  with PlayerDesktop(record) as desktop:            creates the desktop and starts watching; raises DesktopRefused if either is impossible
      process = desktop.start(command, cwd, stdout, stderr, hidden=True)
      ... process.poll() / process.wait(timeout) ...
  desktop.report                                    summary; desktop.breach names a violation

There is no fallback to the user's desktop. This module never switches desktops, sets a foreground window, sends input or changes a setting. It records
process IDs only: no window title and no name of another program. The watcher samples, so it cannot see a change shorter than the recorded maximum gap.
"""
import ctypes
from ctypes import wintypes as w
import os
import subprocess
import threading
import time
import uuid

INTERVAL = .005              # seconds between foreground samples
WINDOWS_EVERY = 1.0          # seconds between scans for owned windows on the user's desktop and on the owned one
AFTER_EXIT = .5              # keep watching this long after the owned processes ended
DESKTOP_READOBJECTS, DESKTOP_CREATEWINDOW = 0x1, 0x2  # deliberately without DESKTOP_SWITCHDESKTOP
CREATE_SUSPENDED, EXTENDED_STARTUPINFO, CREATE_NO_WINDOW = 0x4, 0x80000, 0x08000000
CREATE_UNICODE_ENVIRONMENT = 0x400
STARTF_USESHOWWINDOW, STARTF_USESTDHANDLES = 0x1, 0x100
HANDLE_LIST = 0x20002        # PROC_THREAD_ATTRIBUTE_HANDLE_LIST
QUERY_LIMITED = 0x1000

user = ctypes.WinDLL('user32', use_last_error=True)
kernel = ctypes.WinDLL('kernel32', use_last_error=True)


class STARTUPINFO(ctypes.Structure):
    _fields_ = [('cb', w.DWORD), ('lpReserved', w.LPWSTR), ('lpDesktop', w.LPWSTR), ('lpTitle', w.LPWSTR), ('dwX', w.DWORD), ('dwY', w.DWORD), ('dwXSize', w.DWORD),
                ('dwYSize', w.DWORD), ('dwXCountChars', w.DWORD), ('dwYCountChars', w.DWORD), ('dwFillAttribute', w.DWORD), ('dwFlags', w.DWORD), ('wShowWindow', w.WORD),
                ('cbReserved2', w.WORD), ('lpReserved2', ctypes.c_void_p), ('hStdInput', w.HANDLE), ('hStdOutput', w.HANDLE), ('hStdError', w.HANDLE)]


class STARTUPINFOEX(ctypes.Structure):
    _fields_ = [('info', STARTUPINFO), ('attributes', ctypes.c_void_p)]


class PROCESS_INFORMATION(ctypes.Structure):
    _fields_ = [('process', w.HANDLE), ('thread', w.HANDLE), ('pid', w.DWORD), ('tid', w.DWORD)]


class ACCOUNTING(ctypes.Structure):  # JOBOBJECT_BASIC_ACCOUNTING_INFORMATION
    _fields_ = [('times', ctypes.c_int64 * 4), ('faults', w.DWORD), ('total', w.DWORD), ('active', w.DWORD), ('terminated', w.DWORD)]


EACH_WINDOW = ctypes.WINFUNCTYPE(w.BOOL, w.HWND, w.LPARAM)


def declare(library, name, result, *arguments):
    f = getattr(library, name)
    f.restype, f.argtypes = result, arguments


declare(user, 'CreateDesktopW', w.HANDLE, w.LPCWSTR, w.LPCWSTR, ctypes.c_void_p, w.DWORD, w.DWORD, ctypes.c_void_p)
declare(user, 'CloseDesktop', w.BOOL, w.HANDLE)
declare(user, 'GetProcessWindowStation', w.HANDLE)
declare(user, 'GetThreadDesktop', w.HANDLE, w.DWORD)
declare(user, 'GetUserObjectInformationW', w.BOOL, w.HANDLE, ctypes.c_int, ctypes.c_void_p, w.DWORD, ctypes.POINTER(w.DWORD))
declare(user, 'EnumDesktopWindows', w.BOOL, w.HANDLE, EACH_WINDOW, w.LPARAM)
declare(user, 'GetForegroundWindow', w.HWND)
declare(user, 'GetWindowThreadProcessId', w.DWORD, w.HWND, ctypes.POINTER(w.DWORD))
declare(kernel, 'GetCurrentThreadId', w.DWORD)
declare(kernel, 'CreateProcessW', w.BOOL, w.LPCWSTR, w.LPWSTR, ctypes.c_void_p, ctypes.c_void_p, w.BOOL, w.DWORD, ctypes.c_void_p, w.LPCWSTR, ctypes.c_void_p,
        ctypes.POINTER(PROCESS_INFORMATION))
declare(kernel, 'InitializeProcThreadAttributeList', w.BOOL, ctypes.c_void_p, w.DWORD, w.DWORD, ctypes.POINTER(ctypes.c_size_t))
declare(kernel, 'UpdateProcThreadAttribute', w.BOOL, ctypes.c_void_p, w.DWORD, ctypes.c_size_t, ctypes.c_void_p, ctypes.c_size_t, ctypes.c_void_p, ctypes.c_void_p)
declare(kernel, 'DeleteProcThreadAttributeList', None, ctypes.c_void_p)
declare(kernel, 'CreateJobObjectW', w.HANDLE, ctypes.c_void_p, w.LPCWSTR)
declare(kernel, 'AssignProcessToJobObject', w.BOOL, w.HANDLE, w.HANDLE)
declare(kernel, 'IsProcessInJob', w.BOOL, w.HANDLE, w.HANDLE, ctypes.POINTER(w.BOOL))
declare(kernel, 'QueryInformationJobObject', w.BOOL, w.HANDLE, ctypes.c_int, ctypes.c_void_p, w.DWORD, ctypes.c_void_p)
declare(kernel, 'TerminateJobObject', w.BOOL, w.HANDLE, w.UINT)
declare(kernel, 'OpenProcess', w.HANDLE, w.DWORD, w.BOOL, w.DWORD)
declare(kernel, 'TerminateProcess', w.BOOL, w.HANDLE, w.UINT)
declare(kernel, 'ResumeThread', w.DWORD, w.HANDLE)
declare(kernel, 'WaitForSingleObject', w.DWORD, w.HANDLE, w.DWORD)
declare(kernel, 'GetExitCodeProcess', w.BOOL, w.HANDLE, ctypes.POINTER(w.DWORD))
declare(kernel, 'CloseHandle', w.BOOL, w.HANDLE)


class DesktopRefused(Exception):
    """The player cannot be isolated from the user's desktop, so it was not started."""


def refuse(what):
    raise DesktopRefused(f'{what} (Windows error {ctypes.get_last_error()}); the player was not started and never falls back to the user desktop')


def object_name(handle):
    size = w.DWORD()
    user.GetUserObjectInformationW(handle, 2, None, 0, ctypes.byref(size))  # UOI_NAME
    text = ctypes.create_unicode_buffer(size.value // 2 + 1)
    return text.value if user.GetUserObjectInformationW(handle, 2, text, size, ctypes.byref(size)) else None


def foreground_owner():
    """Process ID that owns the foreground window of the user's desktop; 0 when there is none (for example a locked session)."""
    owner = w.DWORD()
    window = user.GetForegroundWindow()
    if window:
        user.GetWindowThreadProcessId(window, ctypes.byref(owner))
    return owner.value


def window_owners(desktop):
    owners = {}

    def visit(window, _):
        owner = w.DWORD()
        user.GetWindowThreadProcessId(window, ctypes.byref(owner))
        owners[owner.value] = owners.get(owner.value, 0) + 1
        return True
    user.EnumDesktopWindows(desktop, EACH_WINDOW(visit), 0)
    return owners


class OwnedProcess:
    """The part of subprocess.Popen that the runner uses."""

    def __init__(self, information):
        self._handle, self.pid, self.returncode = information.process, information.pid, None

    def poll(self):
        if self.returncode is None and kernel.WaitForSingleObject(self._handle, 0) == 0:
            code = w.DWORD()
            kernel.GetExitCodeProcess(self._handle, ctypes.byref(code))
            self.returncode = code.value
        return self.returncode

    def wait(self, timeout=None):
        end = None if timeout is None else time.monotonic() + timeout
        while self.poll() is None:
            left = 1.0 if end is None else end - time.monotonic()
            if left <= 0:
                raise subprocess.TimeoutExpired(f'process {self.pid}', timeout)
            kernel.WaitForSingleObject(self._handle, int(min(left, 1.0) * 1000) + 1)
        return self.returncode

    def close(self):
        if self._handle:
            self.poll()
            kernel.CloseHandle(self._handle)
            self._handle = None


class PlayerDesktop:
    def __init__(self, record, foreground=None):
        self.record, self.foreground = record, foreground or foreground_owner
        self.desktop = self.job = self.process = self.breach = self.error = self.report = None
        self.samples = self.none = self.owned = self.own_windows = self.user_windows = 0
        self.gap, self.changes, self.known, self.stop = 0.0, [], {}, threading.Event()

    def __enter__(self):
        station = object_name(user.GetProcessWindowStation())
        self.users = user.GetThreadDesktop(kernel.GetCurrentThreadId())  # not a new handle; never closed
        self.user_name = object_name(self.users)
        if (station or '').casefold() != 'winsta0' or (self.user_name or '').casefold() != 'default':
            refuse(f'The runner is on {station}\\{self.user_name}, not on the interactive user desktop, so the foreground cannot be watched')
        self.name = 'KamidoriPlayer-' + uuid.uuid4().hex
        self.desktop = user.CreateDesktopW(self.name, None, None, 0, DESKTOP_READOBJECTS | DESKTOP_CREATEWINDOW, None)
        if not self.desktop:
            refuse('A separate desktop could not be created')
        try:
            self.job = kernel.CreateJobObjectW(None, None)  # no limits: it only identifies the owned process tree
            if not self.job:
                refuse('The owned process group could not be created')
            self.began = time.monotonic()
            self.thread = threading.Thread(target=self.watch, name='foreground watcher', daemon=True)
            self.thread.start()
            while self.samples < 3 and self.thread.is_alive():
                time.sleep(INTERVAL)
            if self.error:
                raise DesktopRefused('The foreground cannot be watched, so the player was not started:\n' + self.error)
        except BaseException:
            self.release()
            raise
        self.location = station + '\\' + self.name
        return self

    def start(self, command, cwd, stdout, stderr, hidden=False):
        """Start one owned process on the separate desktop. Its child processes inherit that desktop."""
        import msvcrt
        streams = [open(os.devnull, 'rb'), stdout, stderr]
        size = ctypes.c_size_t()
        kernel.InitializeProcThreadAttributeList(None, 1, 0, ctypes.byref(size))
        attributes = ctypes.create_string_buffer(size.value)
        information, ready = PROCESS_INFORMATION(), False
        handles = (w.HANDLE * 3)(*[msvcrt.get_osfhandle(s.fileno()) for s in streams])
        try:
            for handle in handles:
                os.set_handle_inheritable(handle, True)
            ready = kernel.InitializeProcThreadAttributeList(attributes, 1, 0, ctypes.byref(size))
            unique = (w.HANDLE * len(set(handles)))(*set(handles))
            if not ready or not kernel.UpdateProcThreadAttribute(attributes, 0, HANDLE_LIST, unique, ctypes.sizeof(unique), None, None):
                refuse('The output handles could not be prepared')
            startup = STARTUPINFOEX()
            startup.info.cb, startup.attributes = ctypes.sizeof(startup), ctypes.addressof(attributes)
            startup.info.lpDesktop = self.location
            startup.info.dwFlags = STARTF_USESTDHANDLES | (STARTF_USESHOWWINDOW if hidden else 0)  # wShowWindow 0 is SW_HIDE
            startup.info.hStdInput, startup.info.hStdOutput, startup.info.hStdError = handles
            line = ctypes.create_unicode_buffer(subprocess.list2cmdline([str(c) for c in command]))
            flags = CREATE_SUSPENDED | EXTENDED_STARTUPINFO | CREATE_NO_WINDOW | CREATE_UNICODE_ENVIRONMENT
            if not kernel.CreateProcessW(None, line, None, None, True, flags, None, str(cwd), ctypes.byref(startup), ctypes.byref(information)):
                raise ctypes.WinError(ctypes.get_last_error())
        finally:
            if ready:
                kernel.DeleteProcThreadAttributeList(attributes)
            for handle in handles:
                os.set_handle_inheritable(handle, False)
            streams[0].close()
        self.process = OwnedProcess(information)
        assigned = kernel.AssignProcessToJobObject(self.job, information.process)  # before its first instruction, so every descendant is included
        if not assigned:
            error = ctypes.get_last_error()
            kernel.TerminateProcess(information.process, 1)
            kernel.CloseHandle(information.thread)
            raise DesktopRefused(f'The owned process could not be identified for the foreground watch (Windows error {error}); it was ended before it ran')
        kernel.ResumeThread(information.thread)
        kernel.CloseHandle(information.thread)
        return self.process

    def active(self):
        """Number of owned processes that are still running, descendants included."""
        info = ACCOUNTING()
        kernel.QueryInformationJobObject(self.job, 1, ctypes.byref(info), ctypes.sizeof(info), None)
        return info.active

    def is_owned(self, pid):
        if not pid or not self.process:
            return False
        handle = kernel.OpenProcess(QUERY_LIMITED, False, pid)
        if not handle:
            return pid == self.process.pid
        member = w.BOOL()
        kernel.IsProcessInJob(handle, self.job, ctypes.byref(member))
        kernel.CloseHandle(handle)
        return bool(member.value)

    def violate(self, message):
        """End only the owned process tree, at once."""
        if not self.breach:
            self.breach = message
            kernel.TerminateJobObject(self.job, 1)

    def watch(self):
        last = scan = None
        try:
            while not self.stop.is_set():
                now = time.monotonic()
                pid = self.foreground()
                if last is not None:
                    self.gap = max(self.gap, now - last)
                last = now
                self.samples += 1
                self.none += pid == 0
                if not self.changes or self.changes[-1][1] != pid:
                    self.changes.append([round(now - self.began, 4), pid])
                    owned = self.is_owned(pid)
                    self.known = {pid: owned}
                elif self.process and not self.known.get(pid) and self.is_owned(pid):
                    self.known = {pid: True}
                if self.known.get(pid):
                    self.owned += 1
                    self.violate(f'owned process {pid} owned the foreground of the user desktop at {now - self.began:.3f} s')
                if self.process and (scan is None or now - scan >= WINDOWS_EVERY):
                    scan = now
                    self.own_windows = max(self.own_windows, sum(n for p, n in window_owners(self.desktop).items() if self.is_owned(p)))
                    found = sum(n for p, n in window_owners(self.users).items() if self.is_owned(p))
                    if found:
                        self.user_windows = max(self.user_windows, found)
                        self.violate(f'owned process created {found} window(s) on the user desktop')
                time.sleep(INTERVAL)
        except BaseException:
            import traceback
            self.error = traceback.format_exc()
            if self.process:
                self.violate('the foreground watcher failed, so the run is unproved')

    def release(self):
        self.stop.set()
        if getattr(self, 'thread', None):
            self.thread.join(5)
        if self.process:
            self.process.close()
        if self.job:
            kernel.CloseHandle(self.job)
        if self.desktop:
            user.CloseDesktop(self.desktop)
        self.job = self.desktop = None

    def __exit__(self, *_):
        left = 0
        try:
            end = time.monotonic() + 5
            while self.active() and time.monotonic() < end:
                time.sleep(.05)
            left = self.active()
            if left:  # helpers of the ended player, for example its codec worker
                kernel.TerminateJobObject(self.job, 1)
            time.sleep(AFTER_EXIT)
        finally:
            self.stop.set()
            self.thread.join(5)
            self.report = dict(desktop=self.name, samples=self.samples, ownedForegroundSamples=self.owned, noForegroundSamples=self.none, foregroundChanges=len(self.changes) - 1,
                               maximumGapMs=round(self.gap * 1000, 1), seconds=round(time.monotonic() - self.began, 1), ownedWindowsOnOwnDesktop=self.own_windows,
                               ownedWindowsOnUserDesktop=self.user_windows, helpersEndedAfterExit=left, breach=self.breach, watcherError=self.error,
                               limit='Sampled: a foreground change shorter than maximumGapMs would not be seen.')
            try:
                with open(self.record, 'x', encoding='utf-8', newline='\n') as f:
                    f.write('seconds\tforegroundOwnerProcessId\n' + ''.join(f'{t}\t{p}\n' for t, p in self.changes))
            finally:
                self.release()
        return False
