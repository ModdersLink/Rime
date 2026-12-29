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
	/// MapRotationEntry, declared in Casablanca, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IMapRotationEntry
	{
		/// <summary>
		/// The type of MapRotationEntry.GameMode, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMapRotationGameMode?: 'MapRotationGameMode' from Havana.<br/>
		/// string: 'CString' from Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		public union GameModeUnion(IMapRotationGameMode?, string);

		/// <remarks>
		/// ShortGameModeName: 'CString' in Casablanca, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: "" in Casablanca, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		string ShortGameModeName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FullGameModeName: 'CString' in Casablanca, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: "" in Casablanca, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		string FullGameModeName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapName: 'CString' in Casablanca, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: "" in Casablanca, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string MapName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FullMapName: 'CString' in Casablanca, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: "" in Casablanca, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		string FullMapName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameMode: 'MapRotationGameMode' in Havana, 'CString' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Havana, LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: "" in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		GameModeUnion GameMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Map: 'MapRotationMap' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IMapRotationMap? Map
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rounds: 'UInt32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 1 in Walrus.<br/>
		/// </remarks>
		uint Rounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideRounds: 'Int32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: -1 in Whiteshark.<br/>
		/// </remarks>
		int OverrideRounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
