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
	/// PTMInputTrackData, declared in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IPTMInputTrackData :
		ILinkTrackData
	{
		/// <remarks>
		/// SignalTracks: 'PropertyTrackBaseData[]' in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IPropertyTrackBaseData?> SignalTracks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PTMPathTrack: 'LayeredTransformTrackData' in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		ILayeredTransformTrackData? PTMPathTrack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredTicks: 'AntRef' in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable in Beyond, Kingston, Talladega, none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, Kingston, Talladega, { AssetRef: null } in FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		IAntRef DesiredTicks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredPosition: 'AntRef' in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable in Beyond, Kingston, Talladega, none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, Kingston, Talladega, { AssetRef: null } in FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		IAntRef DesiredPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredVelocity: 'AntRef' in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable in Beyond, Kingston, Talladega, none in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, Kingston, Talladega, { AssetRef: null } in FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		IAntRef DesiredVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
