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
	/// BWCSMAction_TimeDilation, declared in DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Morrison.<br/>
	/// Default of BWCSMAction.ExecutionRealm: 0 in Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_TimeDilation :
		IBWCSMAction
	{
		/// <summary>
		/// The type of BWCSMAction_TimeDilation.RealTimeDurationOverride, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from DAI.<br/>
		/// IFloatProvider?: 'FloatProvider' from Morrison.<br/>
		/// </remarks>
		public union RealTimeDurationOverrideUnion(float, IFloatProvider?);

		/// <summary>
		/// The type of BWCSMAction_TimeDilation.DilationValue, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from DAI.<br/>
		/// IFloatProvider?: 'FloatProvider' from Morrison.<br/>
		/// </remarks>
		public union DilationValueUnion(float, IFloatProvider?);

		/// <remarks>
		/// RealTimeDurationOverride: 'Float32' in DAI, 'FloatProvider' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, none in Morrison.<br/>
		/// Default: 0.0 in DAI.<br/>
		/// </remarks>
		RealTimeDurationOverrideUnion RealTimeDurationOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeInTime: 'Float32' in DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Morrison.<br/>
		/// Default: 0.3 in DAI, Morrison.<br/>
		/// </remarks>
		float FadeInTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeOutTime: 'Float32' in DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Morrison.<br/>
		/// Default: 0.3 in DAI, Morrison.<br/>
		/// </remarks>
		float FadeOutTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Priority: 'DilationPriority' in DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Morrison.<br/>
		/// Default: 2 in DAI, Morrison.<br/>
		/// </remarks>
		DilationPriority Priority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DilationValue: 'Float32' in DAI, 'FloatProvider' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, none in Morrison.<br/>
		/// Default: 1.0 in DAI.<br/>
		/// </remarks>
		DilationValueUnion DilationValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeDeltaType: 'TimeDeltaType' in DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Morrison.<br/>
		/// Default: 2 in DAI, Morrison.<br/>
		/// </remarks>
		TimeDeltaType TimeDeltaType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideID: 'UInt32' in DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Morrison.<br/>
		/// Default: 0 in DAI, Morrison.<br/>
		/// </remarks>
		uint OverrideID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UniqueId: 'UInt32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		uint UniqueId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Subjects: 'EntityListProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IEntityListProvider? Subjects
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
