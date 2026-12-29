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
	/// HandimateRuntimeSceneOp, declared in Dingo, Dingo_1.0.32.5, FC26, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
	/// </remarks>
	public interface IHandimateRuntimeSceneOp :
		ISceneOpAsset
	{
		/// <summary>
		/// The type of HandimateRuntimeSceneOp.InputJointList, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;string&gt;: 'CString[]' from Dingo_1.0.32.5, FC26.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from Glacier.<br/>
		/// </remarks>
		public union InputJointListUnion(IList<string>, IAssetListAsset?);

		/// <summary>
		/// The type of HandimateRuntimeSceneOp.OutputJointList, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;string&gt;: 'CString[]' from Dingo_1.0.32.5, FC26.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from Glacier.<br/>
		/// </remarks>
		public union OutputJointListUnion(IList<string>, IAssetListAsset?);

		/// <remarks>
		/// MLModel: 'MLModelAsset' in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		IMLModelAsset? MLModel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8b67bb26: 'CString[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<string> _field_0x8b67bb26
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0bb617f5: 'CString[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<string> _field_0x0bb617f5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendWeight: 'AntAsset' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IAntAsset? BlendWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HipsJoint: 'JointMapTemplateIDAsset' in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		IJointMapTemplateIDAsset? HipsJoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AITrajectoryJoint: 'JointMapTemplateIDAsset' in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		IJointMapTemplateIDAsset? AITrajectoryJoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4f5c4242: 'Float32[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<float> _field_0x4f5c4242
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x523a1405: 'Float32[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<float> _field_0x523a1405
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1f6d381c: 'Float32[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<float> _field_0x1f6d381c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7499250f: 'Float32[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<float> _field_0x7499250f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x01d74215: 'Float32[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<float> _field_0x01d74215
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4204fa8c: 'Float32[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<float> _field_0x4204fa8c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BatchSize: 'UInt32' in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		uint BatchSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationUnit: 'Unit' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		Unit AnimationUnit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalNormalize: 'Boolean' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		bool ExternalNormalize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputJointList: 'CString[]' in Dingo_1.0.32.5, FC26, 'AssetListAsset' in Glacier.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		InputJointListUnion InputJointList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputJointList: 'CString[]' in Dingo_1.0.32.5, FC26, 'AssetListAsset' in Glacier.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		OutputJointListUnion OutputJointList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModelOutput: 'Float32[]' in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		IList<float> ModelOutput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrevAITrajMatrix: 'Float32[]' in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		IList<float> PrevAITrajMatrix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputMeanVals: 'Float32[]' in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		IList<float> InputMeanVals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputScaleVals: 'Float32[]' in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		IList<float> InputScaleVals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputMeanVals: 'Float32[]' in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		IList<float> OutputMeanVals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputScaleVals: 'Float32[]' in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		IList<float> OutputScaleVals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
