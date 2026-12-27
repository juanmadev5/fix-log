# FixLog app

Flutter app of FixLog for Windows, Linux, Android, and iOS. Its interface is in Spanish.

## Folder contents

```text
fix_log/
  lib/
    ui/       screens by feature, plus the shared theme, texts, and widgets in core/
    domain/   models, typed exceptions, and abstract repositories
    data/     repositories, API services, and API models
    config/   dependency registration
    routing/  routes and redirects
    utils/    logger, formatting, and error conversion
  test/       tests, with the same folders as lib/
```

Each feature in `ui/` has `view_models/`, with the state of each screen, and `widgets/`, with what the screen shows.

## Configuration

The app calls `http://localhost:5167/api/v1`, or the host's `10.0.2.2` from the Android emulator. To use another address:

```bash
flutter run --dart-define=API_BASE_URL=http://192.168.x.x:5167/api/v1
```

## Commands

Run them from `fix_log/`.

```bash
flutter pub get
flutter run
flutter test
flutter analyze
dart format lib test
```

`test/compose_verification_test.dart` checks the app against the real API. It runs when `docker compose up -d` has started the API, and is skipped otherwise.
