# Image4Net — Open-source image processing for .NET

A modern, cross-platform image processing library for .NET, built from the ground up in C# and intended to be released under the **MIT license**.

The goal is to provide an independent, high-performance alternative to ImageSharp, combining a straightforward developer experience with explicit control over memory, pixel formats, image codecs, and processing pipelines.

> **Project status:** Early development and architectural design. The features and roadmap below describe the project's intended direction, not functionality that is already available in a stable release.

## Why this project exists

This project was born out of frustration.

I applied for an ImageSharp community license on behalf of a non-profit association. My request was denied. Apparently, even a non-profit community can find itself on the wrong side of a *community* license.

Rather than spend more time asking for permission to manipulate pixels, I decided to build my own library.

The idea is simply to create an imaging library that anyone can use, study, modify, and redistribute — whether they are an individual developer, a non-profit organization, a small business or a large company.

**No revenue thresholds. No license keys. No licensing bureaucracy. Just code.**

I respect the considerable engineering effort behind ImageSharp. However, what I cannot accept is having the licensing rules changed out from under me. This project is not a fork, however, and it is not intended to reproduce its implementation. It is an opportunity to build an independent library, with its own architecture, and to make openness a fundamental design principle rather than a conditional privilege.

## Design goals

- **MIT licensing** — Free to use in both open-source and proprietary applications, under the terms of the MIT license.
- **Managed C# core** — No mandatory external native binaries for the core functionality.
- **Cross-platform** — Designed for Windows, Linux, and macOS, with additional targets to be evaluated.
- **Modular architecture** — Independent components for image codecs, processing, color management, metadata, and optional acceleration.
- **Performance** — CPU optimization, SIMD, controlled parallelism, and optional GPU acceleration.
- **Memory efficiency** — Buffer pooling, explicit resource budgets, region-based processing, and incremental decoding where supported.
- **Modern image formats** — A gradual expansion from essential raster formats to newer compression technologies.
- **Developer experience** — A concise high-level API with access to low-level pixel buffers and extensible processing interfaces.
- **Security and reliability** — Robust input validation, resource limits, cancellation, fuzz testing, and reproducible benchmarks.
- **Modern .NET deployment** — Native AOT and trimming compatibility as explicit engineering goals.

## Planned capabilities

| Area | Intended functionality |
| --- | --- |
| Image codecs | BMP, QOI, PNG, JPEG, followed by WebP, GIF, TIFF and modern formats |
| Image transformations | Resize, crop, rotate, flip, padding and affine transformations |
| Filters and compositing | Color adjustments, blur, sharpen, blending and alpha handling |
| Pixel formats | Grayscale, RGB, RGBA and higher-precision representations |
| Metadata and color | EXIF, ICC profiles and controlled color conversions |
| Processing pipelines | Tiled, incremental and demand-driven execution where feasible |
| Acceleration | Scalar CPU, SIMD, multithreading and optional GPU backends |
| Extensions | Drawing, text rendering, web integration and external codecs |

Support for AVIF, HEIF/HEIC and JPEG XL is a longer-term objective, subject to technical feasibility, dependency licensing and relevant patent considerations. Any native or third-party providers will be optional and their licensing requirements will be documented separately.

## Roadmap

- [ ] Define the core architecture, public contracts, and memory model.
- [ ] Implement raster storage, pixel formats, and codec registration.
- [ ] Develop the first managed BMP, QOI, PNG, and JPEG codecs.
- [ ] Implement essential image transformations and filters.
- [ ] Establish automated testing, fuzzing, and performance benchmarks.
- [ ] Optimize CPU execution using SIMD and controlled parallelism.
- [ ] Expand metadata, color management, animation, and codec support.
- [ ] Introduce region-based and demand-driven processing pipelines.
- [ ] Evaluate modern codecs and optional GPU acceleration.
- [ ] Publish stable NuGet packages and developer documentation.

## AI-assisted development and quality assurance

Artificial intelligence (AI) is used as a supporting tool throughout the project's development and quality assurance processes, including:

- **Documentation** — Drafting, reviewing, and validating technical documentation, requirements, and architectural decisions.
- **Security analysis** — Assisting with threat modelling, vulnerability identification, security reviews, and the analysis of potentially unsafe code.
- **Automated testing** — Designing, generating, reviewing, and maintaining automated tests, including edge cases, regression tests, and fuzz testing scenarios.
- **Research and learning** — I don't know everything about image processing (yet), so AI is a valuable tool for researching technical topics, explaining complex concepts, and expanding my knowledge as I work towards this project's goals.

AI-assisted results are subject to maintainer review and independent verification through reproducible tests and established engineering practices. AI is a valid tool, not a substitute for human responsibility or a guarantee of correctness or security.

## Contributing

Contributions, technical discussions, bug reports, and constructive feedback are welcome.

The project aims to prioritize correctness, maintainability, interoperability, transparent licensing, and measurable performance over premature claims of feature parity or speed.

All contributions must be compatible with the project's MIT licensing model and respect the intellectual property and licensing conditions of third-party components.

## License

The project's original source code is intended to be distributed under the **MIT license**, without commercial licensing tiers or activation requirements. Any external components remain subject to their own licenses.

## A note on coding style

I am aware that my naming conventions, commenting style, and approach to class definitions may not always follow established C# conventions. However, this reflects the way I am accustomed to writing code, the style I feel most comfortable working with, and what I find most visually pleasing and elegant to read.

Constructive feedback and suggestions are always welcome, but please do not ask me to completely overhaul my coding style for the sake of convention alone.

I value readability, consistency, maintainability, and technical correctness. Where a stylistic choice genuinely affects any of these aspects, I am always open to discussion.

---

*Open source should be an invitation, not an application process.*
