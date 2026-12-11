# Changelog

Every release of GPAL, GPAL.Image, GPAL.OCR and GPAL.PDF, newest first. GPAL.Image, GPAL.OCR and GPAL.PDF are released only when their own code changes.

## 2.0 (planned)

Changes that would break a working program wait for 2.0. Everything below still works through 1.x.

- Close(bool) is removed; call Close()
- BrowserHelper.KillAllRunningProcesses(bool, IBrowser) is removed; call KillAllRunningProcesses(IBrowser)
- WithServiceAccountKey(GoogleServiceAccountKey) is removed and GoogleServiceAccountKey is internal; pass the key file
- ScrollElementVertical and ScrollElementHorizontal are removed; call ScrollVertical and ScrollHorizontal
- Check() on GPAL.Network.Certificate, Ping and Port is removed; call CheckCertificate(), Ping() and CheckPort()

## 1.3.0

### GPAL

#### Added

- GPAL.OCR reads text from a picture file, every page of a tif, a picture, a browser or application element, or a part of the screen, into a table, text or a text file; it needs the GPAL.OCR package
- GPAL.PDF reads a PDF's text into a table or text, and draws its pages as pictures or picture files, ready for GPAL.OCR; it needs the GPAL.PDF package
- WithRunAt(DateTime) has Windows start a form program once at a date and time, catching up after a start missed while the computer was off; GPAL.StartedAt says RunAt.Scheduled, and WithRunAt(RunAt.Never) removes it

#### Changed

- WithAllThatMatch with a count below 1 acts on one match and warns; WithAllThatMatch() with no count acts on every match
- Saving value lists to an xlsx file with a header asked writes the first row as a plain row, not a bold header
- Check() on GPAL.Network.Certificate, Ping and Port is renamed CheckCertificate(), Ping() and CheckPort(); Check() still works and warns until 2.0
- A peek gives the screen back sooner when its program stops responding

#### Fixed

- WaitFor(selector) waits for the selector as long as the unit of work's wait or the WithWaitFor setting, and up to three seconds when neither is set
- Filling a browser field with empty text clears it
- A browser download of a picture or plain text file that the browser shows in the tab saves the file
- A downloaded file is downloaded in full when the file at its path came from another url
- A failed download of a url leaves no earlier file at its path, with or without a browser
- Appending to a JSON file adds the rows to the list the file holds, keeping its text as written; a file that is not JSON is left as it is
- Appending to an xlsx file adds the rows below those on the matching sheet without repeating the header; a file that cannot be opened is left as it is
- Saving to an xlsx file with the header off writes every column, where columns past the names were dropped
- Saving a grid read from a page or an application keeps its first row
- ScrollWindowVerticalTo and ScrollWindowHorizontalTo work on OttoMagic

### GPAL.OCR

#### Added

- First release: reads text with Tesseract for GPAL.OCR, English included; register it once at startup with GPALOCR.Register()

### GPAL.PDF

#### Added

- First release: reads PDFs with PDFium for GPAL.PDF; register it once at startup with GPALPDF.Register()

## 1.2.0

### GPAL

#### Added

- GPAL.Network.SFtp, Ftp and Ftps download, upload, list and delete files on a server
- GPAL.Network.SSH runs a command on a server and hands back its output and exit code
- GPAL.Network.Certificate reads a server's TLS certificate: when it expires, who issued it, the names it covers and whether its chain is trusted
- GPAL.Network.Ping pings a server and times the reply
- GPAL.Network.Port says whether a TCP port on a server is open and how long it took to connect
- ScrollVerticalTo and ScrollHorizontalTo scroll an element to a position; ScrollWindowVerticalTo and ScrollWindowHorizontalTo scroll the window to one
- GPAL.Tray puts an icon in the system tray with a tooltip, a right-click menu and balloons
- WithMinimizeToTray sends a form to the tray when it is minimized; a double-click on the icon brings it back
- GPAL.Schedule runs a callback every so often with WithEvery, or at the times a cron names with WithCron
- WithRunAt has Windows start a form program at logon, into the tray, or when the computer starts, unseen; GPAL.StartedAt says which started it

#### Changed

- Application actions wait while the program is busy or not responding, up to 30 seconds
- ScrollElementVertical and ScrollElementHorizontal are now ScrollVertical and ScrollHorizontal; the old names still work

#### Fixed

- On OttoMagic, scrolling an element moves it by the pixels asked, as on Selenium and Puppeteer (OttoMagic 1.0.0.4)
- Mail uses the default ports when none are set, and writes GPALMail.yaml only on SaveSettings
- Each GPAL.Mail keeps its own settings file, so a file named on one does not change another
- GPAL.yaml, credentialsConfig.json, AIProvidersConfig.yaml and LLMDigestRules.yaml are written only when saved; a missing file means the defaults
- In GPAL.yaml, a match percentage of 0 and a placeholder, profile folder or archive list with no value mean the defaults
- CredentialsConfig.Save and DigestRulesConfig.Save keep what the file already holds, and leave a file they cannot read as it is
- An AIProvidersConfig.yaml keeps the built-in providers it does not name
- WithImageMatchingPercentage with no value uses the default, 67, and a browser's WithDownloadTimeoutInSec with no value uses GPAL's download timeout
- GPAL.LoadSettings with a file keeps the loggers, handlers and output control set in code
- A setting outside its range is set to the nearest value in range: match percentage 1 to 100, mail ports 1 to 65535, WithMaxMessages at least 1 (0 is every message), download timeout at least 1 second, typing delay and YAML alias limit at least 0
- GPAL.yaml does not hold the form control events are published to, and one already in a GPAL.yaml is ignored
- On applications, selector paths by text, name, value, automation id and class name find elements; text matches an element's name or its value
- An HRef selector path on an application looks the element up by its text
- On applications, ScrollVerticalSmall, ScrollVerticalLarge and their horizontal twins warn when the control cannot scroll that way, as the percent scrolls do
- On an application on a hidden desktop, an image selector is matched against the application's own window and clicked through the control under it
- FillInFrom replaces the whole text of a Notepad++ editor, where it kept only the first character
- Minimize, Maximize and Restore work on an application on a hidden desktop
- On a hidden desktop, a Win32 menu path is clicked through the window's own menu, including paths that name items Item N
- On a hidden desktop, clicking a Win32 toolbar button leaves the front window on the user's desktop in place
- On a hidden desktop, SendString, SendKey, PressModifierKey, hardware clicks, right clicks, Hover and MoveTo work on an application; a key with Ctrl or Alt, or a function key, runs the Win32 menu command it is the shortcut for
- On a hidden desktop, Focus moves the keyboard focus; a menu bar item opens its menu, and an item on an open menu is clicked or hovered
- Reading an image from the clipboard waits while another program has the clipboard open
- A greyed out menu item clicked through the window's menu is not run, and a warning says so
- With WithAutoUpdateWebDriver, each Selenium browser launched after another has closed updates its driver again
- With WithUserAgentFromBrowser, a headless PuppeteerPipe or PuppeteerPipeHW browser reads its user agent from the browser
- With WithUserAgentFromBrowser, a failed user agent lookup leaves the engine as asked and closes the browser it started

## 1.1.4

### GPAL

#### Changed

- GPAL is licensed under the Apache License 2.0, and so is every earlier version

## 1.1.3

### GPAL

#### Changed

- InFrame and InShadowDom wait for their frame or shadow host as long as an action waits for its selector

#### Fixed

- A headless Puppeteer click on an item in an open menu clicks it; the menu no longer closes first
- Entering a same-origin iframe on Puppeteer no longer logs a CDP error

## 1.1.2

### GPAL

#### Changed

- A selector search logs one line with what it found and matched; after a WaitFor, with how long the wait took
- A wait on document.ready logs one line with the status and time, and a warning when the wait runs out
- StartWorkflow logs "Workflow started"

#### Fixed

- The GPAL version and start time are logged when a program turns on console output with WithPublishToConsole
- A splitter is tall enough for every control in its panes; the last one was cut off
- InMainDom, InFrame and InShadowDom publish a failed switch instead of throwing it; a browser that is gone still ends the workflow
- A Selenium browser whose session is lost, or whose windows are all closed, ends the workflow at the next action

## 1.1.1

### GPAL

#### Fixed

- FullScreen works on the Puppeteer engines
- Headless Chrome and Edge maximize and go full screen at the screen's size, not 800x600
- WithWindowSize resizes a browser that is already open
- Restore brings a full screen window back
- A Google service account key file is read correctly

#### Deprecated

- WithServiceAccountKey(GoogleServiceAccountKey); pass the key file or its JSON

## 1.1.0

### GPAL

#### Changed

- Close() ends the browser and its web driver; Release() leaves a browser running
- A selector string is read as CSS or XPath, never both

#### Deprecated

- Close(bool) and KillAllRunningProcesses(bool, IBrowser)

#### Removed

- WithCDPDebugPipe; use AutomationEngine.PuppeteerPipe

#### Added

- .NET 10 build beside the .NET Framework 4.8 build
- Archives open like folders; GPALFile.SaveTo writes zip, gz, tar and 7z
- GPAL.Notify: Slack, Teams, Discord, Google Chat, Telegram, ntfy or any webhook
- Clipboard in and out on browsers and applications
- Applications wait, match and search as browsers do

#### Fixed

- Hidden desktops, tabs and windows on every engine
- Many converter fixes: any format converts to any other without losing data
- Smaller fixes to REST, database parameters and file reading

### GPAL.Image

#### Added

- .NET 10 build beside the .NET Framework 4.8 build

## 1.0.2

### GPAL

#### Changed

- OttoMagic uploads recognize more file types
- Greyed list view rows cannot be ticked
- A button attached with WithCallbackOffUIThread ignores clicks while its handler is running

#### Added

- One-time passwords on GPAL.Credentials: WithOtpSecret, WithOtpQRCode, GetOtpCode and SaveOtpSecretsTo
- GPAL.RegisterQRCodeReader
- List views: WithTickAll, CheckItem and UncheckItem

#### Fixed

- Programs built from the package on .NET Framework get System.ValueTuple.dll
- Placeholders show in inputs, text areas and file selectors, and never become the value
- Password inputs show their placeholder as text

### GPAL.Image

#### Added

- Reads the QR codes WithOtpQRCode takes, phone photos of a screen included

## 1.0.1

### GPAL

#### Changed

- Downloads go straight to the download folder by default; WithPromptForDownload(true) turns the Save As prompt back on
- Network idle on Selenium with Chrome and Edge is counted from the browser, with nothing run in the page
- Network idle waits check every half second
- The stealth Google referrer goes with every GoTo and Get until ClearReferrer or WithUseReferrer clears or replaces it

#### Added

- GPAL.VK_ESCAPE

#### Fixed

- PuppeteerPipe and PuppeteerPipeHW work on Chrome and Edge
- Network idle on Puppeteer
- Drag and drop starts at the selector offset on every engine
- Smaller fixes to downloads, form filling, window sizing and logging

### GPAL.Image

- Released alongside GPAL 1.0.1; no changes

## 1.0.0

### GPAL

- First release

### GPAL.Image

- First release
