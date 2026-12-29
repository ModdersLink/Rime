///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// PrivateGamesBlueprint, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface IPrivateGamesBlueprint :
		IDataContainer
	{
		/// <remarks>
		/// BlueprintType: 'CString' in Casablanca, Kingston.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: "" in Casablanca, Kingston.<br/>
		/// </remarks>
		string BlueprintType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in Casablanca, Kingston.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: "" in Casablanca, Kingston.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvailableGameData: 'AvailableGameData' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { availableMutators: null, availableMaps: null } in Casablanca, Kingston.<br/>
		/// </remarks>
		IAvailableGameData AvailableGameData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlaygroundConstraints: 'PlaygroundConstraints' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IPlaygroundConstraints? PlaygroundConstraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Presets: 'PrivateGamesPlayground[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IPrivateGamesPlayground?> Presets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
