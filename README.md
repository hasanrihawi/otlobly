# Otlobly

A **food-ordering platform** (restaurants, menus, meals, orders, ratings, coupons) made of a REST API, an admin control panel and a customer website. C# / ASP.NET Web API (.NET Framework 4.5) with AngularJS 1.4 front ends built with Gulp and Bower.

> Imported from Bitbucket with its **full commit history** (303 commits, branch `master` plus one more). Committed credentials and keys were redacted (`REDACTED`), so provide your own configuration to run it.

## Solution layout (`Otlobli.sln`)

| Project | Description |
|---|---|
| `Otlobli.Api` | Web API: accounts, restaurants and types, menus and categories, meals and images, orders and order details, ratings, coupons, countries, devices, reports, settings. SignalR hub for real-time order notifications. |
| `Otlobli.Authentication` | ASP.NET Identity, OAuth bearer tokens (JWT), e-mail and SMS services, roles. |
| `Otlobli.DataAccess` | Entity Framework 6 `DbContext`, migrations and data services. |
| `Otlobli.Model` / `Otlobli.Services` | Domain models and business services (AutoMapper). |
| `Otlobli.Tests` | Unit and API tests, including an in-memory test setup. |
| `Otloblee.ControlPanel` | Admin panel for restaurants and menus (web client, Gulp / Bower build). |
| `Otloblee.Website` | Customer-facing website. |
| `Documentation/` | JSON contracts, request and error examples, database design and a PDF overview. |

## Tech stack

C#, ASP.NET Web API 2, Entity Framework 6 (code first), ASP.NET Identity and OAuth, SignalR, AutoMapper, Google push notifications, AngularJS 1.4, Bootstrap 3, Gulp, Bower, Less.

## Run

Open `Otlobli.sln` in Visual Studio, restore NuGet packages, set the connection string and the authentication, e-mail and SMS settings in `Web.config`, apply the EF migrations and run `Otlobli.Api`. Front-end projects: `npm install && bower install && gulp`.
