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
	/// SkaterAudioCollisionEntityData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface ISkaterAudioCollisionEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of SkaterAudioCollisionEntityData.TuningAsset, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x04660f08?: '_type_0x04660f08' from Dingo.<br/>
		/// I_type_0xd78b71a9?: '_type_0xd78b71a9' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union TuningAssetUnion(I_type_0x04660f08?, I_type_0xd78b71a9?);

		/// <remarks>
		/// TuningAsset: '_type_0x04660f08' in Dingo, '_type_0xd78b71a9' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		TuningAssetUnion TuningAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
