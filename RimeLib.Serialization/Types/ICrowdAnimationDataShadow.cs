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
	/// CrowdAnimationDataShadow, declared in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface ICrowdAnimationDataShadow
	{
		/// <summary>
		/// The type of CrowdAnimationDataShadow.Pad1, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Excalibur, FC25, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// ushort: 'UInt16' from FC26.<br/>
		/// </remarks>
		public union Pad1Union(uint, ushort);

		/// <remarks>
		/// Pad1: 'UInt32' in Excalibur, FC25, Glacier, Madden25, Madden26, Morrison, Talladega, 'UInt16' in FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, Glacier, Morrison.<br/>
		/// </remarks>
		Pad1Union Pad1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkeletonIdxAndTargetTrackingIdxAndUnused: 'UInt32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, Glacier, Morrison, Roboto.<br/>
		/// </remarks>
		uint SkeletonIdxAndTargetTrackingIdxAndUnused
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetStaticAnimStartTime: 'UInt16' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, Glacier, Morrison.<br/>
		/// </remarks>
		ushort TargetStaticAnimStartTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimOffset: 'UInt16' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, Glacier, Morrison, Roboto.<br/>
		/// </remarks>
		ushort AnimOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimIndex: 'UInt16' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, Glacier, Morrison, Roboto.<br/>
		/// </remarks>
		ushort AnimIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticAnimStartTime: 'UInt16' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, Glacier, Morrison.<br/>
		/// </remarks>
		ushort StaticAnimStartTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MiscData: 'UInt16' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// </remarks>
		ushort MiscData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
