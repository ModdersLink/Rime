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
	/// FbAssetDataContextComponent, declared in FC25, FC26, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier.<br/>
	/// </remarks>
	public interface IFbAssetDataContextComponent :
		IEcsComponent
	{
		/// <remarks>
		/// ContextName: 'CString' in FC25, FC26, Glacier.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26, Glacier.<br/>
		/// Default: "" in FC25, FC26, Glacier.<br/>
		/// </remarks>
		string ContextName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideContextName: 'CString' in FC25, FC26, Glacier.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26, Glacier.<br/>
		/// Default: "" in FC25, FC26, Glacier.<br/>
		/// </remarks>
		string OverrideContextName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Asset: 'ObjectField_EcsWorkaround' in FC25, FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// Default: { Asset: null } in FC25, FC26, Glacier.<br/>
		/// </remarks>
		IObjectField_EcsWorkaround Asset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
