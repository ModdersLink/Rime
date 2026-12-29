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
	/// EcsCreationPath, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IEcsCreationPath
	{
		/// <summary>
		/// The type of EcsCreationPath.Head, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x818912f0?: '_type_0x818912f0' from Dingo.<br/>
		/// I_type_0x008da374?: '_type_0x008da374' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union HeadUnion(I_type_0x818912f0?, I_type_0x008da374?);

		/// <remarks>
		/// Head: '_type_0x818912f0' in Dingo, '_type_0x008da374' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		HeadUnion Head
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Prefab: 'InstanceReference' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Partition: "00000000-0000-0000-0000-000000000000", Instance: "00000000-0000-0000-0000-000000000000" } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IInstanceReference Prefab
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
