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
	/// PropertyCollectionAsset, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IPropertyCollectionAsset :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of PropertyCollectionAsset.Properties, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IPropertyDeclaration&gt;: 'PropertyDeclaration[]' from Genesis.<br/>
		/// IList&lt;IPropertyChannel&gt;: 'PropertyChannel[]' from Roboto.<br/>
		/// </remarks>
		public union PropertiesUnion(IList<IPropertyDeclaration>, IList<IPropertyChannel>);

		/// <remarks>
		/// Properties: 'PropertyDeclaration[]' in Genesis, 'PropertyChannel[]' in Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		PropertiesUnion Properties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
