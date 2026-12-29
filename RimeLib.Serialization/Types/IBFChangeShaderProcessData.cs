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
	/// BFChangeShaderProcessData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFChangeShaderProcessData :
		IDestructionProcessData
	{
		/// <remarks>
		/// Value: 'BoxedValueRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		BoxedValueRef Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialValue: 'BoxedValueRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		BoxedValueRef InitialValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimeTags: 'MeshMaterialTag[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMeshMaterialTag> RuntimeTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Key: 'ParamDbKeySerialized' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Data: "00000000-0000-0000-0000-000000000000" } in Glacier.<br/>
		/// </remarks>
		IParamDbKeySerialized Key
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReverseAnimation: 'BFChangeShaderProcessAnimationData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { InterpolationMode: 0, Rate: 0.0, InterpolationType: 0 } in Glacier.<br/>
		/// </remarks>
		IBFChangeShaderProcessAnimationData ReverseAnimation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerAnimation: 'BFChangeShaderProcessAnimationData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { InterpolationMode: 0, Rate: 0.0, InterpolationType: 0 } in Glacier.<br/>
		/// </remarks>
		IBFChangeShaderProcessAnimationData TriggerAnimation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
