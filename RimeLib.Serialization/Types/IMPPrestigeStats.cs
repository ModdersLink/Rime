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
	/// MPPrestigeStats, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMPPrestigeStats :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// StatIcons: 'TextureAsset[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ITextureAsset?> StatIcons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stats: 'BWStatAggragationElement[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IBWStatAggragationElement> Stats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatNameLookups: 'CString[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<string> StatNameLookups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
