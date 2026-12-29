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
	/// RecipeMaterialTypeCopyInfo, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI.<br/>
	/// </remarks>
	public interface IRecipeMaterialTypeCopyInfo
	{
		/// <remarks>
		/// MaterialType: 'RecipeMaterialTypes' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		RecipeMaterialTypes MaterialType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParamData: 'RecipeMaterialParamCopyInfo[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IRecipeMaterialParamCopyInfo> ParamData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureData: 'CString[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<string> TextureData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
