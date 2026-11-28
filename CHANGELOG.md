# Changelog

The version at the top of the AwardChecker window matches a heading below.

## 1.0.6

- Require an optional minimum number of counted QSOs for each listed station.
  The results and HTML reports show progress, and contacts with one station
  cannot make up a shortfall at another.
- Add the optional Coltano Marconi 2026 example profile: three counted QSOs
  each with IY5PIS and IQ5PJ, distinct by band, mode group or UTC day.
- Enable and assign several existing modes at once from a resizable,
  two-column checklist. Existing points are preserved and moves are confirmed.
- Add a chronological HTML report alongside the location-section report.
  Both can include operator details from a separate local user profile.
  Details can be entered manually or copied from the read-only DXKeeper log.

## 1.0.5

- Rename AwardScorer to AwardChecker and remove the built-in EUDXF template
  and station list. Existing profiles and defaults remain compatible.

## 1.0.4

- Count distinct bands and modes from counted QSOs in the scoring summary.
  Show distinct mode groups instead when group counting is enabled.

## 1.0.3

- Expand local rule-text parsing and add a user-driven AI prompt and answer
  import workflow with local validation. The app does not contact an AI service.

## 1.0.2

- Make active tabs easier to identify without changing the content fonts.

## 1.0.1

- Add anniversary-rule import and calendar-month duplicate counting.

## 1.0.0

- Initial versioned AwardScorer desktop build for read-only DXKeeper analysis,
  with configurable award rules, UTC eligibility windows and a launcher that
  selects a compatible x86 or x64 database provider.
