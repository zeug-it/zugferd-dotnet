## Run veraPDF through java -jar on every platform

- Add `VeraPdfA3Verifier.ForCliJar(javaPath, cliJarPath, timeout)`: starts `java -jar cli-{version}.jar` with the same fixed PDF/A-3b arguments, timeout and report limits as the executable path, without a shell. This is the supported way on Windows, where the installer's `verapdf.bat` is rejected.
- Both paths must be absolute existing files; the jar path must end in `.jar`. Exit code and XML report are both evaluated as before.
- Tests: argument list and path checks without Java; real validation through Java only with `JAVA_EXECUTABLE` and `VERAPDF_CLI_JAR`, otherwise inconclusive.
