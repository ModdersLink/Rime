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
	/// CrowdAnimationDataDiffShadow, declared in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface ICrowdAnimationDataDiffShadow
	{
		/// <summary>
		/// The type of CrowdAnimationDataDiffShadow.AnimTime, which differs between games.
		/// </summary>
		/// <remarks>
		/// ushort: 'UInt16' from Excalibur, Madden25, Morrison, Roboto, Talladega.<br/>
		/// float: 'Float32' from FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		public union AnimTimeUnion(ushort, float);

		/// <summary>
		/// The type of CrowdAnimationDataDiffShadow.SpeedBlendFactor, which differs between games.
		/// </summary>
		/// <remarks>
		/// ushort: 'UInt16' from Excalibur, Madden25, Morrison, Talladega.<br/>
		/// byte: 'UInt8' from FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		public union SpeedBlendFactorUnion(ushort, byte);

		/// <remarks>
		/// TargetStaticAnimTime: 'UInt16' in Excalibur, Madden25, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Madden25, Morrison, Talladega.<br/>
		/// Default: 0 in Excalibur, Morrison.<br/>
		/// </remarks>
		ushort TargetStaticAnimTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AgentId: 'UInt16' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, Glacier, Morrison, Roboto.<br/>
		/// </remarks>
		ushort AgentId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticAnimTime: 'UInt16' in Excalibur, Madden25, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Madden25, Morrison, Talladega.<br/>
		/// Default: 0 in Excalibur, Morrison.<br/>
		/// </remarks>
		ushort StaticAnimTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimTime: 'UInt16' in Excalibur, Madden25, Morrison, Roboto, Talladega, 'Float32' in FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, Morrison, Roboto, 0.0 in Glacier.<br/>
		/// </remarks>
		AnimTimeUnion AnimTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedBlendFactor: 'UInt16' in Excalibur, Madden25, Morrison, Talladega, 'UInt8' in FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, Glacier, Morrison.<br/>
		/// </remarks>
		SpeedBlendFactorUnion SpeedBlendFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceAnimIndexAndBlendingFlags: 'UInt16' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, Glacier, Morrison, Roboto.<br/>
		/// </remarks>
		ushort SourceAnimIndexAndBlendingFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetAnimIndex: 'UInt16' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, Glacier, Morrison, Roboto.<br/>
		/// </remarks>
		ushort TargetAnimIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimOffset: 'UInt16' in Excalibur, Madden25, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Madden25, Morrison, Roboto, Talladega.<br/>
		/// Default: 0 in Excalibur, Morrison, Roboto.<br/>
		/// </remarks>
		ushort AnimOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetAnimOffset: 'UInt8' in FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		byte TargetAnimOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceAnimOffset: 'UInt8' in FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		byte SourceAnimOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceAnimNextOffset: 'UInt8' in FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		byte SourceAnimNextOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetAnimNextOffset: 'UInt8' in FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		byte TargetAnimNextOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pad1: 'UInt8' in FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		byte Pad1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
