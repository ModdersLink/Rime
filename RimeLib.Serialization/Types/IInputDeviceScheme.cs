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
	/// InputDeviceScheme, declared in Beyond, Excalibur, FC25, Madden25, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, FC25, Madden25, Morrison.<br/>
	/// </remarks>
	public interface IInputDeviceScheme :
		IDataContainer
	{
		/// <remarks>
		/// Identifier: 'InputSchemeDescription' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		IInputSchemeDescription? Identifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Title: 'CString' in Beyond, Excalibur, FC25, Madden25, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, FC25, Madden25, Morrison.<br/>
		/// Default: "" in Beyond, Excalibur, FC25, Madden25, Morrison.<br/>
		/// </remarks>
		string Title
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowedDevices: 'InputDeviceType[]' in Beyond, Excalibur, FC25, Madden25, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, Madden25, Morrison.<br/>
		/// </remarks>
		IList<InputDeviceType> AllowedDevices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Schemes: 'InputScheme[]' in Beyond, Excalibur, FC25, Madden25, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, Madden25, Morrison.<br/>
		/// </remarks>
		IList<IInputScheme?> Schemes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
