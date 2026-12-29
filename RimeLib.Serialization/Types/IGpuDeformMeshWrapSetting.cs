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
	/// GpuDeformMeshWrapSetting, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IGpuDeformMeshWrapSetting :
		IGpuComputeBaseSetting
	{
		/// <remarks>
		/// DeformedSubsets: 'GpuDeformMeshWrapDeformedIdentifier[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IGpuDeformMeshWrapDeformedIdentifier> DeformedSubsets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportSubsets: 'GpuDeformMeshWrapSupportIdentifier[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IGpuDeformMeshWrapSupportIdentifier> SupportSubsets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BaseMesh: 'GpuDeformBaseMeshAsset' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IGpuDeformBaseMeshAsset? BaseMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
