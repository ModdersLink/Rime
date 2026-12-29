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
	/// JiraType, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IJiraType :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// IssueTypeName: 'CString' in Roboto.<br/>
		/// Flags: LayoutImmutable in Roboto.<br/>
		/// Default: "" in Roboto.<br/>
		/// </remarks>
		string IssueTypeName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Fields: 'JiraField[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IJiraField?> Fields
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeyField: 'JiraField' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IJiraField? KeyField
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionField: 'JiraField' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IJiraField? PositionField
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
