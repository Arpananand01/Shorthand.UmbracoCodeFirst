# Analyzers

The `Shorthand.UmbracoCodeFirst.Analyzers` project validates code-first declarations while you
type and during builds. Each diagnostic is implemented by a focused analyzer, and every rule has
its own page with an example.

| Id | Title | Severity |
| -- | ----- | -------- |
| [UCF100](UCF100.md) | Invalid code-first alias | Error |
| [UCF101](UCF101.md) | Duplicate code-first alias | Warning |
| [UCF102](UCF102.md) | Repeated layout configuration should use a shared attribute | Warning |
| [UCF103](UCF103.md) | Repeated validation configuration should use a shared attribute | Info |
| [UCF104](UCF104.md) | Unsupported code-first property type | Warning |
| [UCF105](UCF105.md) | UCFProperty used outside a UCFDocument | Warning |
| [UCF106](UCF106.md) | Invalid content composition target | Warning |
| [UCF107](UCF107.md) | Invalid content composition graph (duplicate, self, cycle) | Warning |
| [UCF108](UCF108.md) | Unknown Umbraco property editor | Error |
| [UCF109](UCF109.md) | Incompatible Umbraco property editor type | Warning |
| [UCF110](UCF110.md) | Incompatible content composition type | Warning |
| [UCF115](UCF115.md) | Invalid collection configuration type | Error |
| [UCF119](UCF119.md) | Default template must be allowed | Error |
| [UCF129](UCF129.md) | UCFMemberProperty used outside a UCFMember | Warning |
| [UCF130](UCF130.md) | MandatoryMessage on a property that is not Mandatory | Warning |
| [UCF131](UCF131.md) | Invalid history cleanup | Warning |
| [UCF132](UCF132.md) | Invalid color picker color | Warning |

The [source generator](../source-generator.md#generator-diagnostics) reports additional errors;
see [generator diagnostic examples](generator-diagnostics.md). That page also documents the
repository-internal editor and icon catalog diagnostics.

Notes:

- Diagnostic help links currently point at the `develop` branch.
- Code fixes are available for UCF100, UCF102, UCF103, UCF105, UCF106, UCF107, UCF108, UCF109,
  UCF115, UCF119, UCF129, UCF130, UCF131 and UCF132, and for the generator diagnostics UCF111,
  UCF114, UCF117, UCF118 and UCF127. Each rule's page describes its fix.
- Alias validity follows Umbraco: letters, combining marks, digits, whitespace, `.` and `-`.
