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
	/// CinebotModeMapData, declared in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
	/// </remarks>
	public interface ICinebotModeMapData :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <remarks>
		/// Overrides: 'CinebotModeOverride[]' in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: none in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		IList<ICinebotModeOverride?> Overrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Priority: 'Float32' in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Default: 0.0 in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		float Priority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InGame: 'Boolean' in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Default: true in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		bool InGame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
