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
	/// PhysicsPipelineDataAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IPhysicsPipelineDataAsset :
		ITableValueAsset
	{
		/// <summary>
		/// The type of PhysicsPipelineDataAsset.PhysicsWorldAsset, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFBPhysicsWorldAsset?: 'FBPhysicsWorldAsset' from Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// IAntAsset?: 'AntAsset' from FC25, Morrison.<br/>
		/// </remarks>
		public union PhysicsWorldAssetUnion(IFBPhysicsWorldAsset?, IAntAsset?);

		/// <remarks>
		/// PhysicsWorldAsset: 'FBPhysicsWorldAsset' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, 'AntAsset' in FC25, Morrison.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		PhysicsWorldAssetUnion PhysicsWorldAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x43626636: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0.0 in Dingo.<br/>
		/// </remarks>
		float _field_0x43626636
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRenderMemory: 'UInt32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 512 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		uint MaxRenderMemory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsWorldPointer: 'PointerAsset' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IPointerAsset? PhysicsWorldPointer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCharacters: 'UInt32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 25 in FC25, Morrison.<br/>
		/// </remarks>
		uint MaxCharacters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideTimeStep: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float OverrideTimeStep
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
