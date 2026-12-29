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
	/// MorphComponentData, declared in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IMorphComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// MeshBlueprint: 'ObjectBlueprint' in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IObjectBlueprint? MeshBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DofSet: 'AntRef' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Pamplona, Tunguska.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		IAntRef DofSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Pamplona, Tunguska.<br/>
		/// Default: false in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
