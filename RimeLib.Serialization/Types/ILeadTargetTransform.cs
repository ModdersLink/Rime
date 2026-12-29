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
	/// LeadTargetTransform, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface ILeadTargetTransform :
		ICSMTransformProvider
	{
		/// <remarks>
		/// TargetTransform: 'TransformProvider' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ITransformProvider? TargetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceTransform: 'TransformProvider' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ITransformProvider? SourceTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VelocityEntity: 'EntityProvider' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IEntityProvider? VelocityEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Speed: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1.0 in DAI.<br/>
		/// </remarks>
		float Speed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
