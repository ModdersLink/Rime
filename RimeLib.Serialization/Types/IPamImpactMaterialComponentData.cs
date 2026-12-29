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
	/// PamImpactMaterialComponentData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamImpactMaterialComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// Realm: 'Realm' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0 in Pamplona.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultSoundMaterial: 'Int32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: -1 in Pamplona.<br/>
		/// </remarks>
		int DefaultSoundMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoneMaterialMappings: 'ImpactMaterialEntry[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IImpactMaterialEntry> ZoneMaterialMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultEffectMaterial: 'MaterialDecl' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { Packed: 0 } in Pamplona.<br/>
		/// </remarks>
		IMaterialDecl DefaultEffectMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
