# Release Notes

## Version X

Date: ???

### Features

- #81: Query log entries for multiple types in sequence order with `TestCaptureLoggerProvider.GetLogEntriesFor`.

### Miscellaneous

- #247: Delegated the monotonic clock to [Stravaig.MonotonicClock](https://github.com/Stravaig-Projects/Stravaig.MonotonicClock) [package](https://www.nuget.org/packages/Stravaig.MonotonicClock).

### Dependencies

- All targets:
  - Remove `Microsoft.SourceLink.GitHub`. Source Link is built into the .NET SDK.
- .NET 9.0 targets:
  - Bump `Microsoft.Extensions.Logging.Abstractions`.
- .NET 10.0 targets:
  - Bump Bump `Microsoft.Extensions.Logging.Abstractions`.
