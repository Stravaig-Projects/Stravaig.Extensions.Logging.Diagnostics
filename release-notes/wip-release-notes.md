# Release Notes

## Version X

Date: ???

### Features

- Query log entries for multiple types in sequence order with `TestCaptureLoggerProvider.GetLogEntriesFor` (#81).

### Miscellaneous

- Delegated the monotonic clock to [Stravaig.MonotonicClock](https://github.com/Stravaig-Projects/Stravaig.MonotonicClock) [package](https://www.nuget.org/packages/Stravaig.MonotonicClock).

### Dependencies

- All targets:
  - Bump `xunit.v3.extensibility.core` to v4.0.0 (Stravaig.Extensions.Logging.Diagnostics.XUnit.v3 package only)
- .NET 9.0 targets:
  - Bump `Microsoft.Extensions.Logging.Abstractions` to v9.0.19.
- .NET 10.0 targets:
  - Bump Bump `Microsoft.Extensions.Logging.Abstractions` to v10.0.11.
