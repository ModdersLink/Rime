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
	/// LightingTrackData, declared in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface ILightingTrackData :
		ITimelineTrackData
	{
		/// <summary>
		/// The type of LightingTrackData.Children, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IEntityTrackBaseData?&gt;: 'EntityTrackBaseData[]' from Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// IList&lt;ILightTrackData?&gt;: 'LightTrackData[]' from Contact, Incom, Walrus.<br/>
		/// </remarks>
		public union ChildrenUnion(IList<IEntityTrackBaseData?>, IList<ILightTrackData?>);

		/// <remarks>
		/// Children: 'EntityTrackBaseData[]' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, 'LightTrackData[]' in Contact, Incom, Walrus.<br/>
		/// Flags: none in Beyond, Contact, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		ChildrenUnion Children
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
