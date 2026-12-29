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
	/// DNNIKEvaluationExample, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IDNNIKEvaluationExample :
		IAntAsset
	{
		/// <remarks>
		/// SampleMethod: 'DNNIKSampleMethod' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Min: { x: 0.0, y: 0.0, z: 0.0 }, Max: { x: 0.0, y: 0.0, z: 0.0 }, NumX: 0, NumY: 0, NumZ: 0 } in FC25, FC26.<br/>
		/// </remarks>
		IDNNIKSampleMethod SampleMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvaluationList: 'DNNIKEvaluation[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IDNNIKEvaluation> EvaluationList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceController: 'ControllerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IControllerAsset? SourceController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
