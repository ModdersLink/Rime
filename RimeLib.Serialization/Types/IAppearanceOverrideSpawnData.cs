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
	/// AppearanceOverrideSpawnData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IAppearanceOverrideSpawnData :
		IExtraSpawnData
	{
		/// <remarks>
		/// AppearanceOverride: 'CreatureAppearanceCustomizations' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { AppearanceCustomizations: { MorphHead: null, MorphHeadNoEars: null, Tint: null }, OverrideName: { StringId: 0 }, MinimumScale: 1.0, MaximumScale: 1.0 } in DAI.<br/>
		/// </remarks>
		ICreatureAppearanceCustomizations AppearanceOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
