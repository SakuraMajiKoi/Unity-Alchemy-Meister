"""Read-only gate for an isolated native trace. Never launches the game."""

import argparse
import ctypes
import ntpath
import os
import sys
from ctypes import wintypes


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--expected", required=True, help="Isolated user's local AppData root")
    args = parser.parse_args()
    if os.name != "nt":
        print("FAIL Windows required")
        return 2

    shell_folder = ctypes.windll.shell32.SHGetFolderPathW
    shell_folder.argtypes = [wintypes.HWND, ctypes.c_int, wintypes.HANDLE, wintypes.DWORD, wintypes.LPWSTR]
    shell_folder.restype = wintypes.HRESULT
    actual = ctypes.create_unicode_buffer(32768)
    if shell_folder(None, 0x801C, None, 0, actual) != 0:
        print("FAIL CSIDL_LOCAL_APPDATA resolution failed")
        return 2

    resolved = ntpath.normcase(ntpath.abspath(actual.value))
    expected = ntpath.normcase(ntpath.abspath(args.expected))
    if resolved != expected:
        print("FAIL CSIDL_LOCAL_APPDATA differs from expected isolated root")
        return 1
    print("PASS CSIDL_LOCAL_APPDATA matches expected root; separate-profile verification still required")
    return 0


if __name__ == "__main__":
    sys.exit(main())
