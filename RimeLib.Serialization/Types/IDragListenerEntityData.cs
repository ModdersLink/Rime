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
	/// DragListenerEntityData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IDragListenerEntityData :
		IInputHandlerEntityData
	{
		/// <remarks>
		/// PayloadType: 'TypeRef' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, none in Dingo, Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// </remarks>
		TypeRef PayloadType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerId: 'LocalPlayerId' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Default: 253 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Morrison, PVZGW3, Roboto.<br/>
		/// </remarks>
		LocalPlayerId PlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PayloadTypeHash: 'UInt32' in PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto, Talladega.<br/>
		/// Default: 0 in PVZGW3, Roboto.<br/>
		/// </remarks>
		uint PayloadTypeHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
