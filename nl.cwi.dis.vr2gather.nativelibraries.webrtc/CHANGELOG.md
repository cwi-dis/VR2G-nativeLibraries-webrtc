# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.9.9] - 2026-11-30

### Fixed

- macOS players built with game-ci get the native libraries inside the app bundle, not next to it (#1)

## [0.9.8] - 2026-11-30

### Changed

- WebRTCConnector v0.9.8, peer unchanged (WebRTCSFU v0.9.6): fixes from the review of the WebRTC transport (VR2Gather#463, WebRTCConnector#26)
- Wrapper for connector API 1.1: `receive_stats`, `get_tile_receive_stats()`, `get_audio_receive_stats()`, `is_peer_ready()`, `api_version` (#2)

## [0.9.7] - 2026-11-28

### Fixed

- WebRTCConnector v0.9.7, peer unchanged (WebRTCSFU v0.9.6)
- Leaving a session no longer crashes the Unity Editor on macOS (WebRTCConnector#11)
- Received control packets no longer corrupt memory (WebRTCConnector#12)

## [0.9.6] - 2025-01-24

### Changed

First release with the new structure.