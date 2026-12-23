## Guard concurrent PDF saves against thread-pool starvation

- Test: eight concurrent `SaveToPdfAsync` calls finish within twice the time of eight sequential calls, plus one second of tolerance. The cause was fixed earlier by scanning the installed fonts once per process and only when a font is missing.
