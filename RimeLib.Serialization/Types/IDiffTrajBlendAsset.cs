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
	/// DiffTrajBlendAsset, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IDiffTrajBlendAsset :
		IBlendAsset
	{
		/// <remarks>
		/// HipsJoint: 'JointMapTemplateIDAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IJointMapTemplateIDAsset? HipsJoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftAuxJoint: 'JointMapTemplateIDAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IJointMapTemplateIDAsset? LeftAuxJoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightAuxJoint: 'JointMapTemplateIDAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IJointMapTemplateIDAsset? RightAuxJoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DofWeightCurvesRef: 'AntAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IAntAsset? DofWeightCurvesRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Curve: 'DiffTrajBlendCurveType' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 1 in FC26.<br/>
		/// </remarks>
		DiffTrajBlendCurveType Curve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendMode: 'DiffTrajBlendMode' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 1 in FC26.<br/>
		/// </remarks>
		DiffTrajBlendMode BlendMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSlaveInsteadOfPose: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: true in FC26.<br/>
		/// </remarks>
		bool UseSlaveInsteadOfPose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
