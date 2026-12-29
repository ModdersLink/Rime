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
	/// EcsLegacyDSubStreamableComponent, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IEcsLegacyDSubStreamableComponent :
		IEcsComponent
	{
		/// <summary>
		/// The type of EcsLegacyDSubStreamableComponent.StreamRealm, which differs between games.
		/// </summary>
		/// <remarks>
		/// EcsStreamRealm: 'EcsStreamRealm' from Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Stream_Realm: 'Stream_Realm' from FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		public union StreamRealmUnion(EcsStreamRealm, Stream_Realm);

		/// <remarks>
		/// PrefabWithDSub: 'PrefabBlueprint' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IPrefabBlueprint? PrefabWithDSub
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamRealm: 'EcsStreamRealm' in Dingo, Dingo_1.0.32.5, Glacier, 'Stream_Realm' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		StreamRealmUnion StreamRealm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoStream: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		bool AutoStream
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
