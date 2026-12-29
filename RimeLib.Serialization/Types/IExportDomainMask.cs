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
	/// ExportDomainMask, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IExportDomainMask :
		IOperation
	{
		/// <remarks>
		/// MaskName: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string MaskName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DomainRules: 'DomainRuleSet' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IDomainRuleSet? DomainRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
