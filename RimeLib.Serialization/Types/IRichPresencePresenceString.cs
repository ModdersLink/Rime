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
	/// RichPresencePresenceString, declared in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IRichPresencePresenceString :
		IDataContainer
	{
		/// <summary>
		/// The type of RichPresencePresenceString.Index, which differs between games.
		/// </summary>
		/// <remarks>
		/// byte: 'UInt8' from Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Roboto, Talladega, Walrus, Warsaw, Whiteshark.<br/>
		/// sbyte: 'Int8' from MOHW, NFS12, Venice.<br/>
		/// </remarks>
		public union IndexUnion(byte, sbyte);

		/// <remarks>
		/// SID: 'CString' in Beyond, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Beyond, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, MOHW, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark, none in FC26, Madden26.<br/>
		/// Default: "" in Beyond, Contact, DAI, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, MOHW, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string SID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Index: 'UInt8' in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Roboto, Talladega, Walrus, Warsaw, Whiteshark, 'Int8' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IndexUnion Index
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Interpolated: 'Boolean' in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, Roboto, Talladega, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool Interpolated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sid: 'CString' in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier, LayoutImmutable in Kingston.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		string Sid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
