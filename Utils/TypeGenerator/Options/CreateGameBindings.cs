using CommandLine;
using System;
using System.Collections.Generic;
using System.Text;

namespace TypeGenerator.Options
{
    [Verb("createGameBindings", HelpText = "Creates a project of binding classes and enums per game, implementing the interfaces from createInterfaces.")]
    internal class CreateGameBindings : CommonOptions
    {
        [Option('s', "schemasPath", HelpText = "Directory of game .jsons, to create the bindings of every game in it.")]
        public string SchemasPath { get; set; } = string.Empty;

        [Option('g', "gamePath", HelpText = "A single game .json, to create the bindings of only that game.")]
        public string GamePath { get; set; } = string.Empty;

        [Option('r', "serializationPath", HelpText = "Directory of the RimeLib.Serialization project, whose Types the bindings implement. Searched for when not given.")]
        public string SerializationPath { get; set; } = string.Empty;
    }
}
