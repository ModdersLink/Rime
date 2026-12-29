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
	/// TimelineAsset, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface ITimelineAsset :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of TimelineAsset.EcsTimelineData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IECSTimelineData?: 'ECSTimelineData' from Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// IEcsTimelineData?: 'EcsTimelineData' from Dingo.<br/>
		/// </remarks>
		public union EcsTimelineDataUnion(IECSTimelineData?, IEcsTimelineData?);

		/// <remarks>
		/// EcsTimelineData: 'ECSTimelineData' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, 'EcsTimelineData' in Dingo.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		EcsTimelineDataUnion EcsTimelineData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceEntityGuid: 'Guid' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		Guid SourceEntityGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimelineCommonData: 'TimelineCommonData' in Kingston, Talladega.<br/>
		/// Flags: none in Kingston, Talladega.<br/>
		/// </remarks>
		ITimelineCommonData TimelineCommonData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
