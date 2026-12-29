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
	/// StringProvider_If, declared in Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Morrison.<br/>
	/// </remarks>
	public interface IStringProvider_If :
		IStringProvider
	{
		/// <remarks>
		/// Condition: 'BoolProvider' in Glacier, Morrison.<br/>
		/// Flags: none in Glacier, Morrison.<br/>
		/// </remarks>
		IBoolProvider? Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IfTrue: 'StringProvider' in Glacier, Morrison.<br/>
		/// Flags: none in Glacier, Morrison.<br/>
		/// </remarks>
		IStringProvider? IfTrue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IfFalse: 'StringProvider' in Glacier, Morrison.<br/>
		/// Flags: none in Glacier, Morrison.<br/>
		/// </remarks>
		IStringProvider? IfFalse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
