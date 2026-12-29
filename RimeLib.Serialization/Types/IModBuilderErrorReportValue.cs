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
	/// ModBuilderErrorReportValue, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IModBuilderErrorReportValue :
		IErrorReportErrorCodeEnumValue
	{
		/// <summary>
		/// The type of ModBuilderErrorReportValue.ErrorReportBuilder, which differs between games.
		/// </summary>
		/// <remarks>
		/// _type_0x24ccc667: '_type_0x24ccc667' from Glacier.<br/>
		/// _type_0x51f54dfb: '_type_0x51f54dfb' from Kingston.<br/>
		/// </remarks>
		public union ErrorReportBuilderUnion(_type_0x24ccc667, _type_0x51f54dfb);

		/// <remarks>
		/// ErrorReportBuilder: '_type_0x24ccc667' in Glacier, '_type_0x51f54dfb' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ErrorReportBuilderUnion ErrorReportBuilder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
