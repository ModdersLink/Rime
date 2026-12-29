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
	/// EcoObjectiveAppearanceSettings, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IEcoObjectiveAppearanceSettings :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// DefaultSocket: 'SocketId' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { NameAsset: null, SelectedSocket: 0 } in Morrison.<br/>
		/// </remarks>
		ISocketId DefaultSocket
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppearancePresets: 'EcoObjectiveAppearance[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IEcoObjectiveAppearance?> AppearancePresets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
