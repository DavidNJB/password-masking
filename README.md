# Password Masking

A simple C# console application that shows how to hide a password while the user types it. Each typed character appears as an asterisk (`*`), and the program locks out after three wrong attempts.

## Features

- Reads keystrokes one at a time with `Console.ReadKey(true)`, so typed characters are never displayed
- Shows an asterisk for every character entered
- Supports **Backspace** to correct mistakes
- Allows a maximum of **3 login attempts**
- Prints a success message on a correct password, or a lockout message and exits after the third failure

## Tech stack

- C#
- .NET Framework 4.7.2
- Visual Studio (console application)

## Requirements

- Windows
- [Visual Studio](https://visualstudio.microsoft.com/) 2019 or newer with the **.NET desktop development** workload
- .NET Framework 4.7.2 developer pack

## Getting started

```bash
git clone https://github.com/DavidNJB/password-masking.git
```

1. Open `Password Masking.sln` in Visual Studio.
2. Press **F5** (or **Ctrl+F5** to run without debugging).
3. Type a password when prompted and press **Enter**.

The expected password is set at the top of `Program.cs` in the `password` variable. Change it to whatever you like.

### Example session

```
Enter password: *******

Login Successful!
```

After three wrong passwords:

```
Incorrect Password!
You have reached the maximum number of attempts
Exiting Program
```

## How it works

1. `Console.ReadKey(true)` reads each key without echoing it to the screen.
2. For printable characters, the program prints `*` and adds the character to a string.
3. On Backspace, it removes the last asterisk from the screen and the last character from the string.
4. When Enter is pressed, the typed string is compared to the stored password.
5. A counter tracks failed attempts and ends the program after the third.

## Limitations

- The password is hardcoded in the source, so this is a demonstration of input masking and not a real authentication system
- Windows only, since it targets .NET Framework

## Ideas for improvement

- Store a hashed password instead of plain text
- Read the password from a config file or environment variable
- Use `SecureString` to avoid keeping the password as a plain string in memory
- Add a configurable attempt limit and a short delay between attempts

## Author

[DavidNJB](https://github.com/DavidNJB)
