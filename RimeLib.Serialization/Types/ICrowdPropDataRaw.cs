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
	/// CrowdPropDataRaw, declared in FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ICrowdPropDataRaw
	{
		/// <remarks>
		/// PropOffsetRotation: 'Vec3' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC25, FC26, Madden25, Madden26, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 PropOffsetRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropOffsetTranslation: 'Vec3' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC25, FC26, Madden25, Madden26, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 PropOffsetTranslation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionName: 'CString' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, none in FC26, Glacier, Madden26.<br/>
		/// Default: "" in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		string PositionName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropOffsetScale: 'Float32' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		float PropOffsetScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropTargetBoneIndex: 'Int32' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		int PropTargetBoneIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropTargetBoneName: 'CString' in FC26, Glacier, Madden26.<br/>
		/// Flags: none in FC26, Glacier, Madden26.<br/>
		/// Default: "" in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		string PropTargetBoneName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
