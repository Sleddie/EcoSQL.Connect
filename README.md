# EcoSQL.Connect

Extends the set of `DbProviderFactory` Select methods.

Provides database configuration classes:
- `ServerInfo`;
- `DatabaseInfo`;
- `SchemaInfo`.

Contains:
- `ConnectionStringParameters` class which is used to build the connection string;
- `ConnectionInfo` and `DbQueryInfo` classes;
- `IDbProviderAdapter` interface and `DbProviderAdapter` abstract class as base for DBMS-specific provider implementations (see [EcoSQL.Dbms](https://github.com/Sleddie/EcoSQL.Dbms)).

---
### Supported platforms:
- .NET 10.0

### Dependencies
| Package | Version |
|---|---:|
| [EcoSQL.Request.NET10](https://www.nuget.org/packages/EcoSQL.Request.NET10/2.0.0) | 2.0.0 |

---
### License
Licensed under the MIT License. See [LICENSE.md](LICENSE.md) for details.
