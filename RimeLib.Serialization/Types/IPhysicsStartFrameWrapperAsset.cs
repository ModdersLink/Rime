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
	/// PhysicsStartFrameWrapperAsset, declared in FC25, Madden25, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, Madden25, Morrison.<br/>
	/// </remarks>
	public interface IPhysicsStartFrameWrapperAsset :
		IControllerAsset
	{
		/// <remarks>
		/// SubjectController: 'ControllerAsset' in FC25, Madden25, Morrison.<br/>
		/// Flags: none in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		IControllerAsset? SubjectController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubjectInitParams: 'Tag' in FC25, Madden25, Morrison.<br/>
		/// Flags: none in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		ITag? SubjectInitParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HipsInfo: 'HipsInfo[]' in FC25, Madden25, Morrison.<br/>
		/// Flags: none in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		IList<IHipsInfo> HipsInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHipsHeightError: 'Float32' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 3.0 in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		float MaxHipsHeightError
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHipsPitchAngleErrorDegrees: 'Float32' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 90.0 in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		float MaxHipsPitchAngleErrorDegrees
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightErrorWeight: 'Float32' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0.6 in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		float HeightErrorWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchAngleErrorWeight: 'Float32' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0.4 in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		float PitchAngleErrorWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HipsIndex: 'Int32' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0 in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		int HipsIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
