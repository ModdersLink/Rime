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
	/// SystemSpecificFieldInfo, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface ISystemSpecificFieldInfo :
		IDataContainer,
		ITimelineGenericData
	{
		/// <remarks>
		/// ContainerName: 'CString' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		string ContainerName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
