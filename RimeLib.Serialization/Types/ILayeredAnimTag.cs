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
	/// LayeredAnimTag, declared in FC25.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25.<br/>
	/// </remarks>
	public interface ILayeredAnimTag :
		IMonitoredTag
	{
		/// <remarks>
		/// FacialExpressionGameState: 'AntAsset' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IAntAsset? FacialExpressionGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FacialExpressionType: 'enumasset_facial_expression_type' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in FC25.<br/>
		/// </remarks>
		enumasset_facial_expression_type FacialExpressionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendType: 'LayeredBlendType' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 0 in FC25.<br/>
		/// </remarks>
		LayeredBlendType BlendType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendInTime: 'Float32' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 8.0 in FC25.<br/>
		/// </remarks>
		float BlendInTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendOutTime: 'Float32' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: 8.0 in FC25.<br/>
		/// </remarks>
		float BlendOutTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
