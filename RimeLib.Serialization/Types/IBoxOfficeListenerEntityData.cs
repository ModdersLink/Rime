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
	/// BoxOfficeListenerEntityData, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IBoxOfficeListenerEntityData :
		IBoxOfficeEventClientEntityData
	{
		/// <remarks>
		/// EventSystem: 'BoxOfficeEventSystemDescription' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IBoxOfficeEventSystemDescription? EventSystem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Event: 'CString' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Madden26, LayoutImmutable in FC25, Madden25, Talladega.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		string Event
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TracelogChannel: 'CString' in Dingo, Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		string TracelogChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivateOnCreation: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Talladega.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool ActivateOnCreation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SendTracelogOnReceive: 'Boolean' in Dingo, Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		bool SendTracelogOnReceive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
