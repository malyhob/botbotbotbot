bot bot bot bot bot bot bot bot bot bot bot botbot bot bot bot bot bot bot bot bot bot bot botbot bot bot bot bot bot bot botbot bot bot botbot bot bot botbot bot bot botbot bot bot botbot bot bot botbot bot bot botbot bot bot botbot bot bot botbot bot bot bot


the project has to have an appsettings.json file to run.
see [example_settings.json](example_settings.json) for an example of a config

uses a sqlite database to track points, forwarded messages, channels to shuffle and names to shuffle from. you can change the path to the database file in the appsettings

available modules:
- "Channels": a public /shuffle command that randomly changes the names of select channels
- "Points": points that track how many times a user has shuffled
- "PeakBoard": messages with a certain amount of reactions are forwarded to a channel
- "Misc": misc. commands, currently /status to ping a space station 14 server and /viber to ping the bot
