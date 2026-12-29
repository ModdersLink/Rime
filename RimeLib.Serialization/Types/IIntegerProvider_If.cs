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
	/// IntegerProvider_If, declared in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IIntegerProvider_If :
		IIntegerProvider
	{
		/// <remarks>
		/// Condition: 'BoolProvider' in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IBoolProvider? Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IfTrue: 'IntegerProvider' in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IIntegerProvider? IfTrue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IfFalse: 'IntegerProvider' in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IIntegerProvider? IfFalse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
