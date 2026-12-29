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
	/// SkaterSimulationComponent, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface ISkaterSimulationComponent :
		IEcsComponent
	{
		/// <summary>
		/// The type of SkaterSimulationComponent.SpawnSettings, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x85dd63a4: '_type_0x85dd63a4' from Dingo.<br/>
		/// I_type_0x57389fa9: '_type_0x57389fa9' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union SpawnSettingsUnion(I_type_0x85dd63a4, I_type_0x57389fa9);

		/// <remarks>
		/// SkaterCoreConfig: 'AntRef' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { AssetRef: null } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IAntRef SkaterCoreConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkateboardEntity: 'EcsEntityHandle' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { State: 0 } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IEcsEntityHandle SkateboardEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnSettings: '_type_0x85dd63a4' in Dingo, '_type_0x57389fa9' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { _field_0x3d58f0b7: true, IsOnBoard: false, _field_0x28bf3740: false } in Dingo, { IsOnBoard: false, _field_0xf8b8ce0b: true, IsLipMount: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		SpawnSettingsUnion SpawnSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
