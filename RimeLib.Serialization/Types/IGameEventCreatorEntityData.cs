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
	/// GameEventCreatorEntityData, declared in Casablanca, Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IGameEventCreatorEntityData :
		IEntityData
	{
		/// <remarks>
		/// LocalPlayerOverride: 'LocalPlayerId' in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// Default: 255 in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		LocalPlayerId LocalPlayerOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TypeNameHash: 'UInt32' in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint TypeNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputProperties: 'GameEventCreatorInputProperty[]' in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IGameEventCreatorInputProperty> InputProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SendToBothPlayers: 'Boolean' in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// Default: false in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool SendToBothPlayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Timeout: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0.0 in Walrus.<br/>
		/// </remarks>
		float Timeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
