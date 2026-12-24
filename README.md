# **DTC for DCS**

This is a fork of [DCS-DTC](https://github.com/the-paid-actor/dcs-dtc), a Windows application that mimics the functions of a Data Cartridge (DTC) for several DCS World aircraft.

- DCS-DTC no longer requires separate installation of .NET Runtime
- Added hundreds of tests and automated quality checks
- Many internal improvements to robustness of how data is handled and passed to DCS
- On the F-16C MFDs page, selecting a page that is already mapped on the same MFD swaps the two pages
- The A-10C has an MFDs page, which sets the pages on OSB 12 to 15 of each MFCD and the page that each MFCD shows
- The A-10C has a LASTE Wind page, which sets the wind and temperature at up to 7 altitudes and the model mode on the CDU's WIND pages
- The A-10C has a CDU page, which sets the speed on the CDU's POSITION and STEER pages to IAS, TAS or GS
- Holding the cockpit upload control with no preset open, or with nothing to upload, shows a message in the cockpit that says how to fix it
- The F10 map waypoint capture has a **Send to Jet** button, which uploads the points without adding them to the DTC preset

I plan to use this as a base to add new features to DCS-DTC. (Mostly to scratch my own itches.)
