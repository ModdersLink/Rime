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
	/// MusculatureTwistAsset, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// Default of MusculatureBaseMuscleAsset.RenderDebugLine: false in FC26.<br/>
	/// </remarks>
	public interface IMusculatureTwistAsset :
		IMusculatureBaseMuscleAsset
	{
		/// <remarks>
		/// Joint1: 'JointMapTemplateIDAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IJointMapTemplateIDAsset? Joint1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTwistThreshold: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 3.14159 in FC25, FC26.<br/>
		/// </remarks>
		float MaxTwistThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MirrorTwistValue: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool MirrorTwistValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
