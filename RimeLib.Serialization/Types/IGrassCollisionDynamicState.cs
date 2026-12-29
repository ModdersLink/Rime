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
	/// GrassCollisionDynamicState, declared in Beyond, FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IGrassCollisionDynamicState
	{
		/// <remarks>
		/// PointColliders: 'PointCollider[]' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<IPointCollider> PointColliders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EllipsoidColliders: 'EllipsoidCollider[]' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<IEllipsoidCollider> EllipsoidColliders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
